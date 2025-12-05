namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8061 =
    | Foo of Foo8060
    | Bar

[<RequireQualifiedAccess>]
module Foo8061 =
    let foo: Foo8061 = Foo8061.Foo Foo8060.foo

    let tryGetFoo (foo: Foo8061) : Foo8060 option =
        match foo with
        | Foo8061.Foo foo -> Some foo
        | Foo8061.Bar -> None
