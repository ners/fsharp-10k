namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2943 =
    | Foo of Foo2942
    | Bar

[<RequireQualifiedAccess>]
module Foo2943 =
    let foo: Foo2943 = Foo2943.Foo Foo2942.foo

    let tryGetFoo (foo: Foo2943) : Foo2942 option =
        match foo with
        | Foo2943.Foo foo -> Some foo
        | Foo2943.Bar -> None
