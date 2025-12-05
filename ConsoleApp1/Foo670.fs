namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo670 =
    | Foo of Foo669
    | Bar

[<RequireQualifiedAccess>]
module Foo670 =
    let foo: Foo670 = Foo670.Foo Foo669.foo

    let tryGetFoo (foo: Foo670) : Foo669 option =
        match foo with
        | Foo670.Foo foo -> Some foo
        | Foo670.Bar -> None
