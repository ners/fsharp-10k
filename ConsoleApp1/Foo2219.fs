namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2219 =
    | Foo of Foo2218
    | Bar

[<RequireQualifiedAccess>]
module Foo2219 =
    let foo: Foo2219 = Foo2219.Foo Foo2218.foo

    let tryGetFoo (foo: Foo2219) : Foo2218 option =
        match foo with
        | Foo2219.Foo foo -> Some foo
        | Foo2219.Bar -> None
