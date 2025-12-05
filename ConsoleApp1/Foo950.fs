namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo950 =
    | Foo of Foo949
    | Bar

[<RequireQualifiedAccess>]
module Foo950 =
    let foo: Foo950 = Foo950.Foo Foo949.foo

    let tryGetFoo (foo: Foo950) : Foo949 option =
        match foo with
        | Foo950.Foo foo -> Some foo
        | Foo950.Bar -> None
