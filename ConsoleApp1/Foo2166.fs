namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2166 =
    | Foo of Foo2165
    | Bar

[<RequireQualifiedAccess>]
module Foo2166 =
    let foo: Foo2166 = Foo2166.Foo Foo2165.foo

    let tryGetFoo (foo: Foo2166) : Foo2165 option =
        match foo with
        | Foo2166.Foo foo -> Some foo
        | Foo2166.Bar -> None
