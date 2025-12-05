namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2913 =
    | Foo of Foo2912
    | Bar

[<RequireQualifiedAccess>]
module Foo2913 =
    let foo: Foo2913 = Foo2913.Foo Foo2912.foo

    let tryGetFoo (foo: Foo2913) : Foo2912 option =
        match foo with
        | Foo2913.Foo foo -> Some foo
        | Foo2913.Bar -> None
