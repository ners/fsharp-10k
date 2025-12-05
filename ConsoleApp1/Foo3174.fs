namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3174 =
    | Foo of Foo3173
    | Bar

[<RequireQualifiedAccess>]
module Foo3174 =
    let foo: Foo3174 = Foo3174.Foo Foo3173.foo

    let tryGetFoo (foo: Foo3174) : Foo3173 option =
        match foo with
        | Foo3174.Foo foo -> Some foo
        | Foo3174.Bar -> None
