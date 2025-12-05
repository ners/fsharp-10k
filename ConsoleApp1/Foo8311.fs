namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8311 =
    | Foo of Foo8310
    | Bar

[<RequireQualifiedAccess>]
module Foo8311 =
    let foo: Foo8311 = Foo8311.Foo Foo8310.foo

    let tryGetFoo (foo: Foo8311) : Foo8310 option =
        match foo with
        | Foo8311.Foo foo -> Some foo
        | Foo8311.Bar -> None
