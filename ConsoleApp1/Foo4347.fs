namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4347 = Foo of Foo4346 | Bar

[<RequireQualifiedAccess>]
module Foo4347 =
    let foo: Foo4347 = Foo4347.Foo Foo4346.foo
