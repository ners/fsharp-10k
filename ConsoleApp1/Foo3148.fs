namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3148 =
    | Foo of Foo3147
    | Bar

[<RequireQualifiedAccess>]
module Foo3148 =
    let foo: Foo3148 = Foo3148.Foo Foo3147.foo

    let tryGetFoo (foo: Foo3148) : Foo3147 option =
        match foo with
        | Foo3148.Foo foo -> Some foo
        | Foo3148.Bar -> None
