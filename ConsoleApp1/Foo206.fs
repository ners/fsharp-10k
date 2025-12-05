namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo206 =
    | Foo of Foo205
    | Bar

[<RequireQualifiedAccess>]
module Foo206 =
    let foo: Foo206 = Foo206.Foo Foo205.foo

    let tryGetFoo (foo: Foo206) : Foo205 option =
        match foo with
        | Foo206.Foo foo -> Some foo
        | Foo206.Bar -> None
