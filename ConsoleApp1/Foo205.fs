namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo205 =
    | Foo of Foo204
    | Bar

[<RequireQualifiedAccess>]
module Foo205 =
    let foo: Foo205 = Foo205.Foo Foo204.foo

    let tryGetFoo (foo: Foo205) : Foo204 option =
        match foo with
        | Foo205.Foo foo -> Some foo
        | Foo205.Bar -> None
