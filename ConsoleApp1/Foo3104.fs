namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3104 =
    | Foo of Foo3103
    | Bar

[<RequireQualifiedAccess>]
module Foo3104 =
    let foo: Foo3104 = Foo3104.Foo Foo3103.foo

    let tryGetFoo (foo: Foo3104) : Foo3103 option =
        match foo with
        | Foo3104.Foo foo -> Some foo
        | Foo3104.Bar -> None
