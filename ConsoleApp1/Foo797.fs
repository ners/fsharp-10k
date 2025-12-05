namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo797 =
    | Foo of Foo796
    | Bar

[<RequireQualifiedAccess>]
module Foo797 =
    let foo: Foo797 = Foo797.Foo Foo796.foo

    let tryGetFoo (foo: Foo797) : Foo796 option =
        match foo with
        | Foo797.Foo foo -> Some foo
        | Foo797.Bar -> None
