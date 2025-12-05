namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4714 =
    | Foo of Foo4713
    | Bar

[<RequireQualifiedAccess>]
module Foo4714 =
    let foo: Foo4714 = Foo4714.Foo Foo4713.foo

    let tryGetFoo (foo: Foo4714) : Foo4713 option =
        match foo with
        | Foo4714.Foo foo -> Some foo
        | Foo4714.Bar -> None
