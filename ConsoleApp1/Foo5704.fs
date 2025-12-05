namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5704 =
    | Foo of Foo5703
    | Bar

[<RequireQualifiedAccess>]
module Foo5704 =
    let foo: Foo5704 = Foo5704.Foo Foo5703.foo

    let tryGetFoo (foo: Foo5704) : Foo5703 option =
        match foo with
        | Foo5704.Foo foo -> Some foo
        | Foo5704.Bar -> None
