namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo346 =
    | Foo of Foo345
    | Bar

[<RequireQualifiedAccess>]
module Foo346 =
    let foo: Foo346 = Foo346.Foo Foo345.foo

    let tryGetFoo (foo: Foo346) : Foo345 option =
        match foo with
        | Foo346.Foo foo -> Some foo
        | Foo346.Bar -> None
