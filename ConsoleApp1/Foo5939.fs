namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5939 =
    | Foo of Foo5938
    | Bar

[<RequireQualifiedAccess>]
module Foo5939 =
    let foo: Foo5939 = Foo5939.Foo Foo5938.foo

    let tryGetFoo (foo: Foo5939) : Foo5938 option =
        match foo with
        | Foo5939.Foo foo -> Some foo
        | Foo5939.Bar -> None
