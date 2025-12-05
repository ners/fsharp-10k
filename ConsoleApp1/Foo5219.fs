namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5219 =
    | Foo of Foo5218
    | Bar

[<RequireQualifiedAccess>]
module Foo5219 =
    let foo: Foo5219 = Foo5219.Foo Foo5218.foo

    let tryGetFoo (foo: Foo5219) : Foo5218 option =
        match foo with
        | Foo5219.Foo foo -> Some foo
        | Foo5219.Bar -> None
