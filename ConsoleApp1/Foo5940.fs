namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5940 =
    | Foo of Foo5939
    | Bar

[<RequireQualifiedAccess>]
module Foo5940 =
    let foo: Foo5940 = Foo5940.Foo Foo5939.foo

    let tryGetFoo (foo: Foo5940) : Foo5939 option =
        match foo with
        | Foo5940.Foo foo -> Some foo
        | Foo5940.Bar -> None
