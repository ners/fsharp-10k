namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5838 =
    | Foo of Foo5837
    | Bar

[<RequireQualifiedAccess>]
module Foo5838 =
    let foo: Foo5838 = Foo5838.Foo Foo5837.foo

    let tryGetFoo (foo: Foo5838) : Foo5837 option =
        match foo with
        | Foo5838.Foo foo -> Some foo
        | Foo5838.Bar -> None
