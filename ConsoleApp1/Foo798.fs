namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo798 =
    | Foo of Foo797
    | Bar

[<RequireQualifiedAccess>]
module Foo798 =
    let foo: Foo798 = Foo798.Foo Foo797.foo

    let tryGetFoo (foo: Foo798) : Foo797 option =
        match foo with
        | Foo798.Foo foo -> Some foo
        | Foo798.Bar -> None
