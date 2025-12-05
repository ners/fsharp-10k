namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5175 =
    | Foo of Foo5174
    | Bar

[<RequireQualifiedAccess>]
module Foo5175 =
    let foo: Foo5175 = Foo5175.Foo Foo5174.foo

    let tryGetFoo (foo: Foo5175) : Foo5174 option =
        match foo with
        | Foo5175.Foo foo -> Some foo
        | Foo5175.Bar -> None
