namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4079 =
    | Foo of Foo4078
    | Bar

[<RequireQualifiedAccess>]
module Foo4079 =
    let foo: Foo4079 = Foo4079.Foo Foo4078.foo

    let tryGetFoo (foo: Foo4079) : Foo4078 option =
        match foo with
        | Foo4079.Foo foo -> Some foo
        | Foo4079.Bar -> None
