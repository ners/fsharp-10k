namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6867 =
    | Foo of Foo6866
    | Bar

[<RequireQualifiedAccess>]
module Foo6867 =
    let foo: Foo6867 = Foo6867.Foo Foo6866.foo

    let tryGetFoo (foo: Foo6867) : Foo6866 option =
        match foo with
        | Foo6867.Foo foo -> Some foo
        | Foo6867.Bar -> None
