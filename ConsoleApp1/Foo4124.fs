namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4124 =
    | Foo of Foo4123
    | Bar

[<RequireQualifiedAccess>]
module Foo4124 =
    let foo: Foo4124 = Foo4124.Foo Foo4123.foo

    let tryGetFoo (foo: Foo4124) : Foo4123 option =
        match foo with
        | Foo4124.Foo foo -> Some foo
        | Foo4124.Bar -> None
