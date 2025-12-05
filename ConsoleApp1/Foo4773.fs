namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4773 =
    | Foo of Foo4772
    | Bar

[<RequireQualifiedAccess>]
module Foo4773 =
    let foo: Foo4773 = Foo4773.Foo Foo4772.foo

    let tryGetFoo (foo: Foo4773) : Foo4772 option =
        match foo with
        | Foo4773.Foo foo -> Some foo
        | Foo4773.Bar -> None
