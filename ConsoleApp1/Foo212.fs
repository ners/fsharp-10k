namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo212 =
    | Foo of Foo211
    | Bar

[<RequireQualifiedAccess>]
module Foo212 =
    let foo: Foo212 = Foo212.Foo Foo211.foo

    let tryGetFoo (foo: Foo212) : Foo211 option =
        match foo with
        | Foo212.Foo foo -> Some foo
        | Foo212.Bar -> None
