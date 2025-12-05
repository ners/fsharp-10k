namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2940 =
    | Foo of Foo2939
    | Bar

[<RequireQualifiedAccess>]
module Foo2940 =
    let foo: Foo2940 = Foo2940.Foo Foo2939.foo

    let tryGetFoo (foo: Foo2940) : Foo2939 option =
        match foo with
        | Foo2940.Foo foo -> Some foo
        | Foo2940.Bar -> None
