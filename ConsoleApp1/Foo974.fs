namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo974 = Foo of Foo973 | Bar

[<RequireQualifiedAccess>]
module Foo974 =
    let foo: Foo974 = Foo974.Foo Foo973.foo
