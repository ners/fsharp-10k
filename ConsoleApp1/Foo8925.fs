namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8925 =
    | Foo of Foo8924
    | Bar

[<RequireQualifiedAccess>]
module Foo8925 =
    let foo: Foo8925 = Foo8925.Foo Foo8924.foo

    let tryGetFoo (foo: Foo8925) : Foo8924 option =
        match foo with
        | Foo8925.Foo foo -> Some foo
        | Foo8925.Bar -> None
