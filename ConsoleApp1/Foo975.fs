namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo975 = Foo of Foo974 | Bar

[<RequireQualifiedAccess>]
module Foo975 =
    let foo: Foo975 = Foo975.Foo Foo974.foo
