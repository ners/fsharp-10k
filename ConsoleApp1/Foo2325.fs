namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2325 =
    | Foo of Foo2324
    | Bar

[<RequireQualifiedAccess>]
module Foo2325 =
    let foo: Foo2325 = Foo2325.Foo Foo2324.foo

    let tryGetFoo (foo: Foo2325) : Foo2324 option =
        match foo with
        | Foo2325.Foo foo -> Some foo
        | Foo2325.Bar -> None
