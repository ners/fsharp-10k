namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4010 =
    | Foo of Foo4009
    | Bar

[<RequireQualifiedAccess>]
module Foo4010 =
    let foo: Foo4010 = Foo4010.Foo Foo4009.foo

    let tryGetFoo (foo: Foo4010) : Foo4009 option =
        match foo with
        | Foo4010.Foo foo -> Some foo
        | Foo4010.Bar -> None
