namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2197 =
    | Foo of Foo2196
    | Bar

[<RequireQualifiedAccess>]
module Foo2197 =
    let foo: Foo2197 = Foo2197.Foo Foo2196.foo

    let tryGetFoo (foo: Foo2197) : Foo2196 option =
        match foo with
        | Foo2197.Foo foo -> Some foo
        | Foo2197.Bar -> None
