namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8561 =
    | Foo of Foo8560
    | Bar

[<RequireQualifiedAccess>]
module Foo8561 =
    let foo: Foo8561 = Foo8561.Foo Foo8560.foo

    let tryGetFoo (foo: Foo8561) : Foo8560 option =
        match foo with
        | Foo8561.Foo foo -> Some foo
        | Foo8561.Bar -> None
