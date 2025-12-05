namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4125 =
    | Foo of Foo4124
    | Bar

[<RequireQualifiedAccess>]
module Foo4125 =
    let foo: Foo4125 = Foo4125.Foo Foo4124.foo

    let tryGetFoo (foo: Foo4125) : Foo4124 option =
        match foo with
        | Foo4125.Foo foo -> Some foo
        | Foo4125.Bar -> None
