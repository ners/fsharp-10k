namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8314 =
    | Foo of Foo8313
    | Bar

[<RequireQualifiedAccess>]
module Foo8314 =
    let foo: Foo8314 = Foo8314.Foo Foo8313.foo

    let tryGetFoo (foo: Foo8314) : Foo8313 option =
        match foo with
        | Foo8314.Foo foo -> Some foo
        | Foo8314.Bar -> None
