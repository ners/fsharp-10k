namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8242 =
    | Foo of Foo8241
    | Bar

[<RequireQualifiedAccess>]
module Foo8242 =
    let foo: Foo8242 = Foo8242.Foo Foo8241.foo

    let tryGetFoo (foo: Foo8242) : Foo8241 option =
        match foo with
        | Foo8242.Foo foo -> Some foo
        | Foo8242.Bar -> None
