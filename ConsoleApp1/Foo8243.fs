namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8243 =
    | Foo of Foo8242
    | Bar

[<RequireQualifiedAccess>]
module Foo8243 =
    let foo: Foo8243 = Foo8243.Foo Foo8242.foo

    let tryGetFoo (foo: Foo8243) : Foo8242 option =
        match foo with
        | Foo8243.Foo foo -> Some foo
        | Foo8243.Bar -> None
