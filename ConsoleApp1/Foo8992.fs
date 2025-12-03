namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8992 = Foo of Foo8991 | Bar

[<RequireQualifiedAccess>]
module Foo8992 =
    let foo: Foo8992 = Foo8992.Foo Foo8991.foo
