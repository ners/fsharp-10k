namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8966 =
    | Foo of Foo8965
    | Bar

[<RequireQualifiedAccess>]
module Foo8966 =
    let foo: Foo8966 = Foo8966.Foo Foo8965.foo

    let tryGetFoo (foo: Foo8966) : Foo8965 option =
        match foo with
        | Foo8966.Foo foo -> Some foo
        | Foo8966.Bar -> None
