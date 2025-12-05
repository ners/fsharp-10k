namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo347 =
    | Foo of Foo346
    | Bar

[<RequireQualifiedAccess>]
module Foo347 =
    let foo: Foo347 = Foo347.Foo Foo346.foo

    let tryGetFoo (foo: Foo347) : Foo346 option =
        match foo with
        | Foo347.Foo foo -> Some foo
        | Foo347.Bar -> None
