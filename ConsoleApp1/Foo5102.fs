namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5102 =
    | Foo of Foo5101
    | Bar

[<RequireQualifiedAccess>]
module Foo5102 =
    let foo: Foo5102 = Foo5102.Foo Foo5101.foo

    let tryGetFoo (foo: Foo5102) : Foo5101 option =
        match foo with
        | Foo5102.Foo foo -> Some foo
        | Foo5102.Bar -> None
