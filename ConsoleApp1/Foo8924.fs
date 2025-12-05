namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8924 =
    | Foo of Foo8923
    | Bar

[<RequireQualifiedAccess>]
module Foo8924 =
    let foo: Foo8924 = Foo8924.Foo Foo8923.foo

    let tryGetFoo (foo: Foo8924) : Foo8923 option =
        match foo with
        | Foo8924.Foo foo -> Some foo
        | Foo8924.Bar -> None
