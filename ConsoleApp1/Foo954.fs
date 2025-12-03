namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo954 = Foo of Foo953 | Bar

[<RequireQualifiedAccess>]
module Foo954 =
    let foo: Foo954 = Foo954.Foo Foo953.foo
