namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2198 =
    | Foo of Foo2197
    | Bar

[<RequireQualifiedAccess>]
module Foo2198 =
    let foo: Foo2198 = Foo2198.Foo Foo2197.foo

    let tryGetFoo (foo: Foo2198) : Foo2197 option =
        match foo with
        | Foo2198.Foo foo -> Some foo
        | Foo2198.Bar -> None
