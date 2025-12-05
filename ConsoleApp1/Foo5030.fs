namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5030 =
    | Foo of Foo5029
    | Bar

[<RequireQualifiedAccess>]
module Foo5030 =
    let foo: Foo5030 = Foo5030.Foo Foo5029.foo

    let tryGetFoo (foo: Foo5030) : Foo5029 option =
        match foo with
        | Foo5030.Foo foo -> Some foo
        | Foo5030.Bar -> None
