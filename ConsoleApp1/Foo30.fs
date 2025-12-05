namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo30 =
    | Foo of Foo29
    | Bar

[<RequireQualifiedAccess>]
module Foo30 =
    let foo: Foo30 = Foo30.Foo Foo29.foo

    let tryGetFoo (foo: Foo30) : Foo29 option =
        match foo with
        | Foo30.Foo foo -> Some foo
        | Foo30.Bar -> None
