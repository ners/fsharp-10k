namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7607 =
    | Foo of Foo7606
    | Bar

[<RequireQualifiedAccess>]
module Foo7607 =
    let foo: Foo7607 = Foo7607.Foo Foo7606.foo

    let tryGetFoo (foo: Foo7607) : Foo7606 option =
        match foo with
        | Foo7607.Foo foo -> Some foo
        | Foo7607.Bar -> None
