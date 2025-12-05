namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo144 =
    | Foo of Foo143
    | Bar

[<RequireQualifiedAccess>]
module Foo144 =
    let foo: Foo144 = Foo144.Foo Foo143.foo

    let tryGetFoo (foo: Foo144) : Foo143 option =
        match foo with
        | Foo144.Foo foo -> Some foo
        | Foo144.Bar -> None
