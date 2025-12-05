namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2105 =
    | Foo of Foo2104
    | Bar

[<RequireQualifiedAccess>]
module Foo2105 =
    let foo: Foo2105 = Foo2105.Foo Foo2104.foo

    let tryGetFoo (foo: Foo2105) : Foo2104 option =
        match foo with
        | Foo2105.Foo foo -> Some foo
        | Foo2105.Bar -> None
