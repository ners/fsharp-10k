namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6057 = Foo of Foo6056 | Bar

[<RequireQualifiedAccess>]
module Foo6057 =
    let foo: Foo6057 = Foo6057.Foo Foo6056.foo
