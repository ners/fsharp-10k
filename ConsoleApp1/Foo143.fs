namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo143 =
    | Foo of Foo142
    | Bar

[<RequireQualifiedAccess>]
module Foo143 =
    let foo: Foo143 = Foo143.Foo Foo142.foo

    let tryGetFoo (foo: Foo143) : Foo142 option =
        match foo with
        | Foo143.Foo foo -> Some foo
        | Foo143.Bar -> None
