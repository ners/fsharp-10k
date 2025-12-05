namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5103 =
    | Foo of Foo5102
    | Bar

[<RequireQualifiedAccess>]
module Foo5103 =
    let foo: Foo5103 = Foo5103.Foo Foo5102.foo

    let tryGetFoo (foo: Foo5103) : Foo5102 option =
        match foo with
        | Foo5103.Foo foo -> Some foo
        | Foo5103.Bar -> None
