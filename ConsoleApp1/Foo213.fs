namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo213 =
    | Foo of Foo212
    | Bar

[<RequireQualifiedAccess>]
module Foo213 =
    let foo: Foo213 = Foo213.Foo Foo212.foo

    let tryGetFoo (foo: Foo213) : Foo212 option =
        match foo with
        | Foo213.Foo foo -> Some foo
        | Foo213.Bar -> None
