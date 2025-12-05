namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8562 =
    | Foo of Foo8561
    | Bar

[<RequireQualifiedAccess>]
module Foo8562 =
    let foo: Foo8562 = Foo8562.Foo Foo8561.foo

    let tryGetFoo (foo: Foo8562) : Foo8561 option =
        match foo with
        | Foo8562.Foo foo -> Some foo
        | Foo8562.Bar -> None
