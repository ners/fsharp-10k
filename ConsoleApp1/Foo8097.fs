namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8097 =
    | Foo of Foo8096
    | Bar

[<RequireQualifiedAccess>]
module Foo8097 =
    let foo: Foo8097 = Foo8097.Foo Foo8096.foo

    let tryGetFoo (foo: Foo8097) : Foo8096 option =
        match foo with
        | Foo8097.Foo foo -> Some foo
        | Foo8097.Bar -> None
