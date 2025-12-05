namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8838 =
    | Foo of Foo8837
    | Bar

[<RequireQualifiedAccess>]
module Foo8838 =
    let foo: Foo8838 = Foo8838.Foo Foo8837.foo

    let tryGetFoo (foo: Foo8838) : Foo8837 option =
        match foo with
        | Foo8838.Foo foo -> Some foo
        | Foo8838.Bar -> None
