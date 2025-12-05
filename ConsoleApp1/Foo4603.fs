namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4603 =
    | Foo of Foo4602
    | Bar

[<RequireQualifiedAccess>]
module Foo4603 =
    let foo: Foo4603 = Foo4603.Foo Foo4602.foo

    let tryGetFoo (foo: Foo4603) : Foo4602 option =
        match foo with
        | Foo4603.Foo foo -> Some foo
        | Foo4603.Bar -> None
