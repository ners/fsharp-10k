namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5270 =
    | Foo of Foo5269
    | Bar

[<RequireQualifiedAccess>]
module Foo5270 =
    let foo: Foo5270 = Foo5270.Foo Foo5269.foo

    let tryGetFoo (foo: Foo5270) : Foo5269 option =
        match foo with
        | Foo5270.Foo foo -> Some foo
        | Foo5270.Bar -> None
