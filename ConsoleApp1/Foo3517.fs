namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3517 =
    | Foo of Foo3516
    | Bar

[<RequireQualifiedAccess>]
module Foo3517 =
    let foo: Foo3517 = Foo3517.Foo Foo3516.foo

    let tryGetFoo (foo: Foo3517) : Foo3516 option =
        match foo with
        | Foo3517.Foo foo -> Some foo
        | Foo3517.Bar -> None
